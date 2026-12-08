using OpenGrind.Core;

namespace OpenGrind.Session;

/// Where the tests a person added to a coding question are kept between visits (`custom_test` in user.db), a question to a list.
public interface ICustomTestStoring
{
    List<CustomTest> CustomTests(string question);
    /// Keeps `tests` as the question's; an empty list forgets them.
    void SaveCustomTests(List<CustomTest> tests, string question, DateTimeOffset at);
}
