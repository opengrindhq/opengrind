/** Only members who follow the author now may see the post. */
class Followers implements Audience {
    @Override
    public boolean allows(User viewer, User author) {
        return viewer.following.contains(author.name);
    }
}
