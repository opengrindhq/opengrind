import java.util.HashSet;
import java.util.Set;

class Solution {
    public int findSpecialInteger(int[] arr) {
        // Counts each distinct value by reading the whole array. Correct, but slow on long arrays.
        double needed = arr.length / 4.0;
        Set<Integer> distinct = new HashSet<>();
        for (int x : arr) distinct.add(x);
        for (int value : distinct) {
            int count = 0;
            for (int x : arr) {
                if (x == value) count++;
            }
            if (count > needed) return value;
        }
        return -1;
    }
}
