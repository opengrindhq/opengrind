class TwoSum {
    private final List<Integer> numbers = new ArrayList<>();

    public void add(int number) {
        numbers.add(number);
    }

    public boolean find(int value) {
        int n = numbers.size();
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                int total = numbers.get(i) + numbers.get(j);
                if (total == value) return true;
            }
        }
        return false;
    }
}
