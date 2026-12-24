class Solution {
    public int scheduleCourse(int[][] courses) {
        Arrays.sort(courses, (a, b) -> a[1] - b[1]);
        PriorityQueue<Integer> taken = new PriorityQueue<>(Collections.reverseOrder()); // a max-heap of durations
        int total = 0; // days used by the courses taken
        for (int[] course : courses) {
            int duration = course[0], lastDay = course[1];
            taken.add(duration);
            int needed = total + duration;
            total = needed;
            if (needed > lastDay) {
                int longest = taken.poll(); // may be the course just added
                total = needed - longest;
            }
        }
        return taken.size();
    }
}
