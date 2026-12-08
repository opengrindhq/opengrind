interface PlaybackMode {
    /** The queue index to start next, or -1 if nothing should start. */
    int next(int position, int size, boolean ended);
}
