class Solution {
    public int scheduleCourse(int[][] courses) {
        Arrays.sort(courses, (a, b) -> a[1] - b[1]);
        PriorityQueue<Integer> taken = new PriorityQueue<>(Collections.reverseOrder());
        long total = 0;
        for (int[] c : courses) {
            taken.add(c[0]);
            total += c[0];
            if (total > c[1]) {
                total -= taken.poll();
            }
        }
        return taken.size();
    }
}
