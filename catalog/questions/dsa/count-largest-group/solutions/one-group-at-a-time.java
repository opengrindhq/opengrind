import java.util.ArrayList;
import java.util.List;

class Solution {
    public int countLargestGroup(int n) {
        List<Integer> sizes = new ArrayList<>();
        int placed = 0;
        int group = 0;
        while (placed < n) {
            group++;
            List<Integer> members = new ArrayList<>();
            for (int x = 1; x <= n; x++) {
                int total = 0;
                for (int rest = x; rest > 0; rest /= 10) total += rest % 10;
                if (total == group) members.add(x);
            }
            int size = members.size();
            sizes.add(size);
            placed += size;
        }
        int largest = 0;
        for (int size : sizes) largest = Math.max(largest, size);
        int count = 0;
        for (int size : sizes) {
            if (size == largest) count++;
        }
        return count;
    }
}
