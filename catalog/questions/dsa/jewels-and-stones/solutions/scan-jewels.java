class Solution {
    public int numJewelsInStones(String jewels, String stones) {
        int count = 0;
        for (int i = 0; i < stones.length(); i++) {
            char stone = stones.charAt(i);
            for (int j = 0; j < jewels.length(); j++) {
                char jewel = jewels.charAt(j);
                if (jewel == stone) {
                    count++;
                    break;  // a stone counts once, so stop at its match
                }
            }
        }
        return count;
    }
}
