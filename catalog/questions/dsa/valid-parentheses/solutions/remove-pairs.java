class Solution {
    public boolean isValid(String s) {
        String previous = null;
        while (!s.equals(previous)) {
            previous = s;
            s = s.replace("()", "").replace("[]", "").replace("{}", "");
        }
        return s.isEmpty();
    }
}
