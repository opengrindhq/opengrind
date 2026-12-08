class Solution {
    public int numJewelsInStones(String jewels, String stones) {
        Set<Character> jewelTypes = new HashSet<>();
        for (char c : jewels.toCharArray()) jewelTypes.add(c);
        int count = 0;
        for (char c : stones.toCharArray()) {
            if (jewelTypes.contains(c)) count++;
        }
        return count;
    }
}
