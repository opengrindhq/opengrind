import java.util.ArrayList;
import java.util.List;

class Solution {
    public boolean[] splitTeamsEqually(int[] numbers) {
        boolean[] result = new boolean[numbers.length];
        for (int i = 0; i < numbers.length; i++) {
            int n = numbers[i];
            List<Integer> even = new ArrayList<>();
            List<Integer> odd = new ArrayList<>();
            for (int low = 1; low <= n / low; low++) {
                int remainder = n % low;
                if (remainder == 0) {
                    int high = n / low;
                    // A square's root is its own partner, so it goes in once.
                    int[] pair = low == high ? new int[] {low} : new int[] {low, high};
                    for (int d : pair) {
                        if (d % 2 == 0) {
                            even.add(d);
                        } else {
                            odd.add(d);
                        }
                    }
                }
            }
            result[i] = even.size() == odd.size();
        }
        return result;
    }
}
