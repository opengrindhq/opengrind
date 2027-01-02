import java.util.ArrayList;
import java.util.List;

class Solution {
    public String kthLuckyNumber(int k) {
        List<String> lucky = new ArrayList<>();
        lucky.add("");  // place 1 holds the empty start
        int place = 1;
        while (lucky.size() <= k) {
            String parent = lucky.get(place - 1);
            lucky.add(parent + "4");
            lucky.add(parent + "7");
            place++;
        }
        return lucky.get(k);
    }
}
