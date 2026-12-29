class Solution {
    public int minTimeToPublishComics(int comics, int[] printing, int binders, int minutes) {
        // One entry for each printer: {the minute its next comic would be printed, its minutes for one comic}.
        PriorityQueue<int[]> heap = new PriorityQueue<>((a, b) -> Integer.compare(a[0], b[0]));
        for (int t : printing) heap.add(new int[] {t, t});
        int[] finish = new int[comics]; // finish[j] is the minute comic j is bound
        for (int j = 0; j < comics; j++) {
            int[] top = heap.poll();
            int ready = top[0], t = top[1];
            int nextReady = ready + t;
            heap.add(new int[] {nextReady, t});
            // Binders free up in order, so comic j gets the binder that comic j - binders used.
            int freeAt = j >= binders ? finish[j - binders] : 0;
            int start = Math.max(ready, freeAt);
            int done = start + minutes;
            finish[j] = done;
        }
        return finish[comics - 1];
    }
}
