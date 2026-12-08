/** Moves on to the next entry, and stops after the last one. */
class Linear implements PlaybackMode {
    @Override
    public int next(int position, int size, boolean ended) {
        return position + 1 < size ? position + 1 : -1;
    }
}
