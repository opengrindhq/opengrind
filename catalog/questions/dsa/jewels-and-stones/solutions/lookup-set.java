import java.util.HashSet;

class Solution {
    public int numJewelsInStones(String jewels, String stones) {
        int count = 0;
        HashSet<Character> jewelTypes = new HashSet<>();
        for (int j = 0; j < jewels.length(); j++) {
            char jewel = jewels.charAt(j);
            jewelTypes.add(jewel);
        }
        for (int i = 0; i < stones.length(); i++) {
            char stone = stones.charAt(i);
            if (jewelTypes.contains(stone)) {
                count++;
            }
        }
        return count;
    }
}
