class Solution {
    public int countKeyChanges(String s) {
        char[] keys = new char[s.length()];
        for (int k = 0; k < keys.length; k++) {
            keys[k] = Character.toLowerCase(s.charAt(k));  // x and X both become x, the key they share
        }
        int changes = 0;
        for (int i = 1; i < keys.length; i++) {
            char before = keys[i - 1];
            char key = keys[i];
            if (key != before) changes++;
        }
        return changes;
    }
}
