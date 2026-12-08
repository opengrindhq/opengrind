/** Plays the current song again when it ends, and otherwise leaves the choice to another rule. */
class RepeatOne implements PlaybackMode {
    private final PlaybackMode otherwise;

    RepeatOne(PlaybackMode otherwise) {
        this.otherwise = otherwise;
    }

    @Override
    public int next(int position, int size, boolean ended) {
        if (ended && position >= 0) {
            return position;
        }
        return otherwise.next(position, size, ended);
    }
}
