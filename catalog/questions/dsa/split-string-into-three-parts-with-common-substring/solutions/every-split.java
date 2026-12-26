class Solution {
    public boolean canSplit(String s) {
        int n = s.length();
        for (int i = 1; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                String front = s.substring(0, i), middle = s.substring(i, j), back = s.substring(j);
                if ((middle.contains(front) && back.contains(front))
                        || (front.contains(middle) && back.contains(middle))
                        || (front.contains(back) && middle.contains(back))) {
                    return true;
                }
            }
        }
        return false;
    }
}
