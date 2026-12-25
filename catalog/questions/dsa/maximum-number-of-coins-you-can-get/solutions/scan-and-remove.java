import java.util.ArrayList;
import java.util.Collections;
import java.util.List;

class Solution {
    public int maxCoins(int[] piles) {
        List<Integer> arr = new ArrayList<>();
        for (int pile : piles) {
            arr.add(pile);
        }
        int total = 0;
        int rounds = arr.size() / 3;

        for (int r = 0; r < rounds; r++) {
            Integer mx1 = Collections.max(arr); // the first participant's pile
            arr.remove(mx1); // an Integer removes by value, an int by position
            Integer mx2 = Collections.max(arr); // yours
            arr.remove(mx2);
            total += mx2;
            Integer mn = Collections.min(arr); // the third participant's pile
            arr.remove(mn);
        }

        return total;
    }
}
