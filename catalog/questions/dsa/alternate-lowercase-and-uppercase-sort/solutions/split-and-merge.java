class Solution {
    public String sortAlternating(String s) {
        StringBuilder lo = new StringBuilder();
        StringBuilder up = new StringBuilder();
        for (char c : s.toCharArray()) {
            if (c >= 'a' && c <= 'z') lo.append(c);
            else up.append(c);
        }
        char[] lower = lo.toString().toCharArray();
        char[] upper = up.toString().toCharArray();
        Arrays.sort(lower);
        Arrays.sort(upper);
        StringBuilder out = new StringBuilder();
        int i = 0;
        while (i < lower.length && i < upper.length) {
            out.append(lower[i]).append(upper[i]);
            i++;
        }
        for (int j = i; j < lower.length; j++) out.append(lower[j]);
        for (int j = i; j < upper.length; j++) out.append(upper[j]);
        return out.toString();
    }
}
