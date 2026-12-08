class Solution {
    public int compareVersion(String version1, String version2) {
        int i = 0, j = 0;
        while (i < version1.length() || j < version2.length()) {
            // Read each revision as a number, then step past the dot after it.
            long a = 0;
            while (i < version1.length() && version1.charAt(i) != '.') {
                a = a * 10 + (version1.charAt(i) - '0');
                i++;
            }
            i++;
            long b = 0;
            while (j < version2.length() && version2.charAt(j) != '.') {
                b = b * 10 + (version2.charAt(j) - '0');
                j++;
            }
            j++;
            if (a != b) {
                return a < b ? -1 : 1;
            }
        }
        return 0;
    }
}
