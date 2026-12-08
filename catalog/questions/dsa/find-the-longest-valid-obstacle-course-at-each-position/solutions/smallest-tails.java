class Solution {
    public int[] longestObstacleCourseAtEachPosition(int[] obstacles) {
        int n = obstacles.length;
        // tails[L]: the smallest height that ends a course of length L + 1 seen so far.
        int[] tails = new int[n];
        int size = 0;
        int[] answer = new int[n];
        for (int i = 0; i < n; i++) {
            int h = obstacles[i];
            int lo = 0, hi = size;
            while (lo < hi) {
                int mid = (lo + hi) / 2;
                if (tails[mid] <= h) {
                    lo = mid + 1;
                } else {
                    hi = mid;
                }
            }
            tails[lo] = h;
            if (lo == size) size++;
            answer[i] = lo + 1;
        }
        return answer;
    }
}
