class Solution {
    public int findMaximizedCapital(int k, int w, int[] profits, int[] capital) {
        int n = profits.length;
        int[][] projects = new int[n][];
        for (int i = 0; i < n; i++) projects[i] = new int[]{capital[i], profits[i]};
        Arrays.sort(projects, (a, b) -> Integer.compare(a[0], b[0]));  // least cash needed first
        PriorityQueue<Integer> affordable = new PriorityQueue<>(Collections.reverseOrder());  // largest profit on top
        int joined = 0;  // how many projects have joined the heap so far
        long cash = w;
        for (int round = 0; round < k; round++) {
            while (joined < n && projects[joined][0] <= cash) {
                int profit = projects[joined][1];
                affordable.offer(profit);
                joined++;
            }
            if (affordable.isEmpty()) break;
            int best = affordable.poll();
            cash += best;
        }
        return (int) cash;
    }
}
