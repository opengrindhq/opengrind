class Solution {
    public int countMatches(String[][] items, String ruleKey, String ruleValue) {
        int field = ruleKey.equals("type") ? 0 : (ruleKey.equals("color") ? 1 : 2);
        int count = 0;
        for (String[] item : items) {
            if (item[field].equals(ruleValue)) {
                count++;
            }
        }
        return count;
    }
}
