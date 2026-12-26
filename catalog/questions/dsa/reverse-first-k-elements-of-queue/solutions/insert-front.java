class Solution {
    public int[] reverseFirstK(int[] queue, int k) {
        List<Integer> out = new ArrayList<>();
        for (int i = 0; i < k; i++) {
            out.add(0, queue[i]);
        }
        for (int i = k; i < queue.length; i++) {
            out.add(queue[i]);
        }
        return out.stream().mapToInt(Integer::intValue).toArray();
    }
}
