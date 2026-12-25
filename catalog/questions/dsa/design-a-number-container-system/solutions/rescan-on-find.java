class NumberContainers {
    private Map<Integer, Integer> numberAt = new HashMap<>();  // index -> the number it holds now

    public NumberContainers() {}

    public void change(int index, int number) {
        numberAt.put(index, number);
    }

    public int find(int number) {
        int best = -1;
        for (Map.Entry<Integer, Integer> entry : numberAt.entrySet()) {
            int index = entry.getKey();
            int held = entry.getValue();
            if (held == number && (best == -1 || index < best)) best = index;
        }
        return best;
    }
}
