class Solution {
    public int[] moveMarbles(int[] positions, int[] sources, int[] targets) {
        int[] marbles = positions.clone();
        for (int s = 0; s < sources.length; s++) {
            int src = sources[s], dst = targets[s];
            for (int i = 0; i < marbles.length; i++) {
                if (marbles[i] == src) marbles[i] = dst;
            }
        }
        TreeSet<Integer> distinct = new TreeSet<>();
        for (int p : marbles) distinct.add(p);
        int[] result = new int[distinct.size()];
        int k = 0;
        for (int p : distinct) result[k++] = p;
        return result;
    }
}
