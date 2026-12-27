class Solution {
    public int[] longestObstacleCourseAtEachPosition(int[] obstacles) {
        int n = obstacles.length;
        // tails[k]: the lowest height that can end a course of length k + 1.
        int[] tails = new int[n];
        int size = 0;
        int[] answer = new int[n];
        for (int i = 0; i < n; i++) {
            int h = obstacles[i];
            // pos: the first kept height taller than h. Heights equal to h are passed: h can follow them.
            int lo = 0, hi = size;
            while (lo < hi) {
                int mid = (lo + hi) / 2;
                if (tails[mid] <= h) {
                    lo = mid + 1;
                } else {
                    hi = mid;
                }
            }
            int pos = lo;
            tails[pos] = h;
            if (pos == size) size++;
            answer[i] = pos + 1;
        }
        return answer;
    }
}
