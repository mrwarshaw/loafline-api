public sealed class LoafType : EntityBase
{
    public string Name { get; set;} = String.Empty;
    public string? Ingredients { get; set; } = null;
    public string? PictureUrl { get; set; } = null;

    private LoafType() { }

    public static LoafType Create(string name, string? ingredients = null, string? pictureUrl = null)
    {
        ValidateInputs(name, ingredients, pictureUrl);

        return new LoafType
        {
            Name = name,
            Ingredients = ingredients,
            PictureUrl = pictureUrl
        };
    }

    public void Update(string name, string? ingredients = null, string? pictureUrl = null)
    {
        ValidateInputs(name, ingredients, pictureUrl);
        Name = name;
        Ingredients = ingredients;
        PictureUrl = pictureUrl;
        UpdateLastModified();
    }

    private static void ValidateInputs(string name, string? ingredients, string? pictureUrl)
    {
        if (String.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name cannot be empty", nameof(name));
        
        Uri? uriResult;
        if (pictureUrl != null && (!Uri.TryCreate(pictureUrl, UriKind.RelativeOrAbsolute, out uriResult)
            ||
            !new [] { Uri.UriSchemeHttp, Uri.UriSchemeHttps }.Contains(uriResult.Scheme)))
            throw new ArgumentException("Picture URL must be a valid http/s URL", nameof(pictureUrl));
    }
}