import java.util.ArrayList;
import java.util.List;

class Solution {
    public void duplicateZeros(int[] arr) {
        int n = arr.length;
        // A Java array can't grow, so the inserts happen in a list.
        List<Integer> list = new ArrayList<>();
        for (int x : arr) list.add(x);
        int i = 0;
        while (i < list.size()) {
            int value = list.get(i);
            if (value == 0) {
                list.add(i + 1, 0);
                i += 2;
            } else {
                i += 1;
            }
        }
        for (int j = 0; j < n; j++) arr[j] = list.get(j);
    }
}
