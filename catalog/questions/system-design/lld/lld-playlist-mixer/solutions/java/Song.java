/** One song, with what a rule may ask about it. */
class Song {
    final String id;
    final String genre;
    final String language;

    Song(String id, String genre, String language) {
        this.id = id;
        this.genre = genre;
        this.language = language;
    }
}
