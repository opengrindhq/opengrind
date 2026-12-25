import java.util.ArrayList;
import java.util.List;

class Solution {
    public boolean canWinNim(int n) {
        List<Boolean> wins = new ArrayList<>();
        wins.add(false);  // facing 0 stones: the other player just took the last one
        for (int pile = 1; pile <= n; pile++) {
            boolean win = false;
            for (int take = 1; take <= Math.min(pile, 3); take++) {
                int left = pile - take;
                if (!wins.get(left)) {
                    win = true;
                    break;
                }
            }
            wins.add(win);
        }
        return wins.get(n);
    }
}
