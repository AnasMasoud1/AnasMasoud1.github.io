namespace AnasPortfolio.Models;

/// <summary>Settings shared by both languages (Content/site.json).</summary>
public record SiteSettings(
    string PublicUrl,
    string Email,
    string PhoneDisplay,
    string PhoneInternational,
    string LinkedIn,
    string GitHub,
    string CvFile,
    string Web3FormsAccessKey)
{
    /// <summary>Path prefix when the site lives in a sub-folder, e.g. "/portfolio". Empty at a domain root.</summary>
    public string BasePath { get; init; } = "";

    /// <summary>True once the CV file is in wwwroot/files. The download button is hidden until then.</summary>
    public bool HasCv { get; init; }

    public bool HasEmail => Email.Length > 0;

    /// <summary>Requests can arrive by email through Web3Forms, or through the visitor's own email app.</summary>
    public bool CanSendByEmail => HasEmail || Web3FormsAccessKey.Length > 0;

    public string Tel => "tel:+" + PhoneInternational;
    public string WhatsApp => "https://wa.me/" + PhoneInternational;
}

/// <summary>All visible text for one language (Content/en.json and Content/ar.json).</summary>
public record PageContent(
    string Lang,
    string Dir,
    Meta Meta,
    Nav Nav,
    Hero Hero,
    About About,
    Skills Skills,
    Projects Projects,
    Experience Experience,
    ServiceList Services,
    RequestForm Form,
    Contact Contact,
    Footer Footer,
    NotFound NotFound);

public record Meta(string Title, string Description, string JobTitle);

public record Nav(
    string SkipToContent, string MainMenu, string Menu, string OtherLanguage, string OtherLanguageCode, string ToggleTheme,
    IReadOnlyList<Link> Links);

public record Link(string Text, string Target);

public record Hero(
    string Name, string Title, string Statement, string Availability, string PhotoAlt,
    string DownloadCv, string RequestService, string Contact);

public record About(string Heading, IReadOnlyList<string> Paragraphs, IReadOnlyList<Fact> Facts);

public record Fact(string Label, string Value);

public record Skills(string Heading, IReadOnlyList<SkillGroup> Groups);

public record SkillGroup(string Name, IReadOnlyList<string> Items);

public record Projects(
    string Heading, FeaturedProject Featured, DetailedProject Second, string OthersHeading, IReadOnlyList<Project> Others);

/// <summary>A medium-size project: summary, features and stack.</summary>
public record DetailedProject(
    string Name, string Summary, string FeaturesHeading, IReadOnlyList<Project> Features,
    string StackHeading, IReadOnlyList<string> Stack);

public record FeaturedProject(
    string Name, string Summary, string ProblemHeading, string Problem, string SolutionHeading, string Solution,
    IReadOnlyList<Fact> Numbers, string HighlightsHeading, IReadOnlyList<Project> Highlights,
    string StackHeading, IReadOnlyList<string> Stack, string AiNote, RadiusDemo Demo);

public record Project(string Name, string Description, string? Tech = null);

public record RadiusDemo(string Heading, string Help, string RadiusLabel, string Unit, string Result, string Note, string MapAlt);

public record Experience(
    string Heading, string PointsLabel, IReadOnlyList<Job> Jobs, string EducationHeading, Job Education,
    string WorkshopsHeading, IReadOnlyList<string> Workshops);

public record Job(string Period, string Role, string Company, IReadOnlyList<string> Points);

public record ServiceList(string Heading, string Intro, string QuoteLink, IReadOnlyList<Project> Items);

public record RequestForm(
    string Heading, string Intro, string Name, string Email, string Phone, string Service, string ServicePlaceholder,
    string OtherService, string Budget, string Timeline, IReadOnlyList<string> Timelines, string Details,
    string DetailsHelp, string Optional, string Send, string SendWhatsApp, FormMessages Messages);

public record FormMessages(
    string Required, string InvalidEmail, string InvalidPhone, string DetailsTooShort, string Sending, string Sent,
    string Failed, string OpenedEmail, string OpenedWhatsApp, string Subject);

public record Contact(string Heading, string Intro, string Email, string Phone, string WhatsApp, string WhatsAppAction);

public record Footer(string Copyright, string BackToTop);

public record NotFound(string Heading, string Text, string Link);
