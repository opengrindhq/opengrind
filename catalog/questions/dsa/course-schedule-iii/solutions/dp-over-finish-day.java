class Solution {
    public int scheduleCourse(int[][] courses) {
        Arrays.sort(courses, (a, b) -> a[1] - b[1]);
        int limit = courses[courses.length - 1][1]; // the latest last day
        // best[t]: the most courses that take exactly t days in total with every last day met, or -1 if none.
        int[] best = new int[limit + 1];
        Arrays.fill(best, -1);
        best[0] = 0;
        for (int[] course : courses) {
            int duration = course[0], lastDay = course[1];
            for (int t = lastDay; t >= duration; t--) { // downward, so a course is never counted twice
                int before = t - duration;
                if (best[before] >= 0) best[t] = Math.max(best[t], best[before] + 1);
            }
        }
        int most = 0;
        for (int count : best) most = Math.max(most, count);
        return most;
    }
}
