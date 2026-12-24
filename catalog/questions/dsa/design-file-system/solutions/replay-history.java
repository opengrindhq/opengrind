class FileSystem {
    private record Entry(String path, int value) {}

    private final List<Entry> history = new ArrayList<>();  // every create that worked, in order

    private static String parentOf(String path) {
        int cut = path.lastIndexOf('/');
        return cut == 0 ? "/" : path.substring(0, cut);
    }

    private Map<String, Integer> replay() {
        Map<String, Integer> table = new HashMap<>();
        for (Entry entry : history) {
            String parent = parentOf(entry.path());
            if (parent.equals("/") || table.containsKey(parent)) table.put(entry.path(), entry.value());
        }
        return table;
    }

    public boolean createPath(String path, int value) {
        Map<String, Integer> table = replay();
        if (table.containsKey(path)) return false;
        String parent = parentOf(path);
        if (!parent.equals("/") && !table.containsKey(parent)) return false;
        history.add(new Entry(path, value));
        return true;
    }

    public int get(String path) {
        Map<String, Integer> table = replay();
        return table.getOrDefault(path, -1);
    }
}
