class LogSystem {
    private final List<Integer> ids = new ArrayList<>();
    private final List<String> stamps = new ArrayList<>();

    private static int cut(String granularity) {
        // How many characters of "YYYY:MM:DD:HH:MM:SS" each granularity keeps.
        switch (granularity) {
            case "Year": return 4;
            case "Month": return 7;
            case "Day": return 10;
            case "Hour": return 13;
            case "Minute": return 16;
            default: return 19;
        }
    }

    public LogSystem() {}

    public void put(int id, String timestamp) {
        ids.add(id);
        stamps.add(timestamp);
    }

    public int[] retrieve(String start, String end, String granularity) {
        int n = cut(granularity);
        String lo = start.substring(0, n), hi = end.substring(0, n);
        List<Integer> found = new ArrayList<>();
        for (int i = 0; i < ids.size(); i++) {
            String key = stamps.get(i).substring(0, n);
            if (lo.compareTo(key) <= 0 && key.compareTo(hi) <= 0) found.add(ids.get(i));
        }
        int[] result = new int[found.size()];
        for (int i = 0; i < result.length; i++) result[i] = found.get(i);
        Arrays.sort(result);
        return result;
    }
}
