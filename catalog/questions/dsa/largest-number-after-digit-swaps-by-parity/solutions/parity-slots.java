class Solution {
    public int largestInteger(int num) {
        String s = Integer.toString(num);
        List<Integer> evens = new ArrayList<>();
        List<Integer> odds = new ArrayList<>();
        for (char c : s.toCharArray()) {
            int d = c - '0';
            if (d % 2 == 0) evens.add(d); else odds.add(d);
        }
        evens.sort(Collections.reverseOrder());
        odds.sort(Collections.reverseOrder());
        int ei = 0, oi = 0;
        int result = 0;
        for (char c : s.toCharArray()) {
            int d = c - '0';
            int pick = d % 2 == 0 ? evens.get(ei++) : odds.get(oi++);
            result = result * 10 + pick;
        }
        return result;
    }
}
