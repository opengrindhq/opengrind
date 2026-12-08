/** One post: who wrote it, what kind it is and who may see it. */
class Post {
    final String id;
    final int number;
    final User author;
    final PostKind kind;
    final String content;
    final Audience audience;
    final long at;

    Post(String id, int number, User author, PostKind kind, String content, Audience audience, long at) {
        this.id = id;
        this.number = number;
        this.author = author;
        this.kind = kind;
        this.content = content;
        this.audience = audience;
        this.at = at;
    }
}
