import java.util.ArrayList;
import java.util.List;

class Solution {
    public int minSumOfLengths(int[] arr, int target) {
        List<int[]> windows = new ArrayList<>();
        int n = arr.length;
        for (int start = 0; start < n; start++) {
            int total = 0;
            for (int end = start; end < n; end++) {
                total += arr[end];
                if (total == target) windows.add(new int[] {start, end});
                if (total >= target) break;
            }
        }
        int best = -1;
        for (int i = 0; i < windows.size(); i++) {
            for (int j = i + 1; j < windows.size(); j++) {
                int[] first = windows.get(i), second = windows.get(j);
                if (first[1] < second[0] || second[1] < first[0]) {
                    int length = (first[1] - first[0] + 1) + (second[1] - second[0] + 1);
                    if (best == -1 || length < best) best = length;
                }
            }
        }
        return best;
    }
}
