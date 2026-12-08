/** Moves on to the next entry, and goes back to the first after the last one. */
class RepeatAll implements PlaybackMode {
    @Override
    public int next(int position, int size, boolean ended) {
        if (size == 0) {
            return -1;
        }
        return position + 1 < size ? position + 1 : 0;
    }
}
