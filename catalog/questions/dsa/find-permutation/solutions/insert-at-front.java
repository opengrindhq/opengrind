import java.util.ArrayList;
import java.util.List;

class Solution {
    public int[] findPermutation(String s) {
        int n = s.length() + 1;
        int[] result = new int[n];
        List<Integer> held = new ArrayList<>();
        int out = 0;
        for (int i = 0; i < n; i++) {
            int number = i + 1;
            // The newest number goes to the front, so the list always falls. Every held number moves along one place.
            held.add(0, number);
            if (i == n - 1 || s.charAt(i) == 'I') {
                // A rise, or the end of the pattern, lets the list be written from its front.
                for (int value : held) {
                    result[out++] = value;
                }
                held.clear();
            }
        }
        return result;
    }
}
