/** One member: a name, a profile, and the rule for who may look at it. */
class Member {
    final String name;
    final Profile profile = new Profile();
    Visibility visibility = Visibility.named("public");

    Member(String name) {
        this.name = name;
    }
}
