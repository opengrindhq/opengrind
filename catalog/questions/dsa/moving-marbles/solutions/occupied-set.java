class Solution {
    public int[] moveMarbles(int[] positions, int[] sources, int[] targets) {
        TreeSet<Integer> occupied = new TreeSet<>();
        for (int p : positions) occupied.add(p);
        for (int i = 0; i < sources.length; i++) {
            int src = sources[i], dst = targets[i];
            occupied.remove(src);
            occupied.add(dst);
        }
        int[] result = new int[occupied.size()];
        int k = 0;
        for (int p : occupied) result[k++] = p;
        return result;
    }
}
