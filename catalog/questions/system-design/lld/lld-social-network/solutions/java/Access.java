/** The one gate that says whether a member may see a post. */
class Access {
    boolean canSee(User viewer, Post post) {
        User author = post.author;
        if (viewer == author) {
            return true;
        }
        if (viewer.blocked.contains(author.name) || author.blocked.contains(viewer.name)) {
            return false;
        }
        return post.audience.allows(viewer, author);
    }
}
