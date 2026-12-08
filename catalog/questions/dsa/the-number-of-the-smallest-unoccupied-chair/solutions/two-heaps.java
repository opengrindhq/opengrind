class Solution {
    public int smallestChair(int[][] times, int targetFriend) {
        Integer[] order = new Integer[times.length];
        for (int i = 0; i < order.length; i++) order[i] = i;
        Arrays.sort(order, (a, b) -> times[a][0] - times[b][0]);

        PriorityQueue<Integer> empty = new PriorityQueue<>();
        PriorityQueue<int[]> seated = new PriorityQueue<>((a, b) -> a[0] - b[0]);
        int nextNew = 0;
        for (int i : order) {
            int arrive = times[i][0];
            int leave = times[i][1];
            while (!seated.isEmpty() && seated.peek()[0] <= arrive) {
                empty.add(seated.poll()[1]);
            }
            int chair = empty.isEmpty() ? nextNew++ : empty.poll();
            if (i == targetFriend) return chair;
            seated.add(new int[]{leave, chair});
        }
        return -1;
    }
}
