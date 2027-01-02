class Solution {
    public int longestSubstringWithAtMostKNormal(String s, boolean[] isNormal, int k) {
        int left = 0, normals = 0, best = 0;
        for (int right = 0; right < s.length(); right++) {
            if (isNormal[right]) normals++;
            while (normals > k) {
                if (isNormal[left]) normals--;
                left++;
            }
            int length = right - left + 1;
            best = Math.max(best, length);
        }
        return best;
    }
}
