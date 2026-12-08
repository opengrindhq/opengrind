class Solution {
    public List<String> findStrobogrammatic(int n) {
        if (n == 1) return new ArrayList<>(Arrays.asList("0", "1", "8"));
        String[][] outer = {{"1", "1"}, {"6", "9"}, {"8", "8"}, {"9", "6"}};
        String[][] inner = {{"1", "1"}, {"6", "9"}, {"8", "8"}, {"9", "6"}, {"0", "0"}};
        List<String[]> halves = new ArrayList<>();
        halves.add(new String[] {"", ""});
        for (int depth = 0; depth < n / 2; depth++) {
            String[][] options = depth == 0 ? outer : inner;
            List<String[]> next = new ArrayList<>();
            for (String[] h : halves)
                for (String[] o : options)
                    next.add(new String[] {h[0] + o[0], h[1] + o[1]});
            halves = next;
        }
        String[] middles = n % 2 == 1 ? new String[] {"0", "1", "8"} : new String[] {""};
        List<String> result = new ArrayList<>();
        for (String[] h : halves)
            for (String m : middles)
                result.add(h[0] + m + new StringBuilder(h[1]).reverse().toString());
        return result;
    }
}
