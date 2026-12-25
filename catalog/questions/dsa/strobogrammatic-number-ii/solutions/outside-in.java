class Solution {
    public List<String> findStrobogrammatic(int n) {
        if (n == 1) return new ArrayList<>(Arrays.asList("0", "1", "8"));
        String[][] outer = {{"1", "1"}, {"6", "9"}, {"8", "8"}, {"9", "6"}};
        String[][] inner = {{"1", "1"}, {"6", "9"}, {"8", "8"}, {"9", "6"}, {"0", "0"}};
        // Each pair fills one place from the left and its turned digit from the right.
        List<String[]> halves = new ArrayList<>();
        halves.add(new String[] {"", ""});
        for (int depth = 0; depth < n / 2; depth++) {
            String[][] options = depth == 0 ? outer : inner;
            List<String[]> grown = new ArrayList<>();
            for (String[] half : halves)
                for (String[] o : options)
                    grown.add(new String[] {half[0] + o[0], half[1] + o[1]});
            halves = grown;
        }
        String[] middles = n % 2 == 1 ? new String[] {"0", "1", "8"} : new String[] {""};
        List<String> result = new ArrayList<>();
        for (String[] half : halves)
            for (String middle : middles)
                // right was filled from the end of the number, so it is read backwards here.
                result.add(half[0] + middle + new StringBuilder(half[1]).reverse().toString());
        return result;
    }
}
