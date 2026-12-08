class Solution {
    public int minTimeToPublishComics(int comics, int[] printing, int binders, int minutes) {
        PriorityQueue<int[]> heap = new PriorityQueue<>((a, b) -> Integer.compare(a[0], b[0]));
        for (int t : printing) heap.add(new int[] {t, t});
        int[] finish = new int[comics];
        for (int j = 0; j < comics; j++) {
            int[] top = heap.poll();
            int ready = top[0];
            heap.add(new int[] {ready + top[1], top[1]});
            int freeAt = j >= binders ? finish[j - binders] : 0;
            finish[j] = Math.max(ready, freeAt) + minutes;
        }
        return finish[comics - 1];
    }
}
