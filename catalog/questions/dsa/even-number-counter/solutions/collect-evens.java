import java.util.ArrayList;
import java.util.List;

class Solution {
    public int countEvens(int[] nums) {
        List<Integer> evens = new ArrayList<>();
        for (int x : nums) {
            if (x % 2 == 0) evens.add(x);
        }
        return evens.size();
    }
}
