class Solution {
    public int countKeyChanges(String s) {
        int changes = 0;
        for (int i = 1; i < s.length(); i++) {
            char before = Character.toLowerCase(s.charAt(i - 1));
            char key = Character.toLowerCase(s.charAt(i));
            if (key != before) changes++;
        }
        return changes;
    }
}
