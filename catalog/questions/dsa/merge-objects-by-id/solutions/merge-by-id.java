class Solution {
    public List<String> mergeObjectsById(String[] first, String[] second) {
        Map<Integer, TreeMap<String, Integer>> merged = new HashMap<>();
        for (String s : first) {
            TreeMap<String, Integer> obj = parse(s);
            merged.put(obj.get("id"), obj);
        }
        for (String s : second) {
            TreeMap<String, Integer> obj = parse(s);
            merged.computeIfAbsent(obj.get("id"), k -> new TreeMap<>()).putAll(obj);
        }
        List<Integer> ids = new ArrayList<>(merged.keySet());
        Collections.sort(ids);
        List<String> out = new ArrayList<>();
        for (int id : ids) {
            StringBuilder text = new StringBuilder("{\"id\": ").append(id);
            for (Map.Entry<String, Integer> e : merged.get(id).entrySet()) {
                if (!e.getKey().equals("id")) text.append(", \"").append(e.getKey()).append("\": ").append(e.getValue());
            }
            out.add(text.append("}").toString());
        }
        return out;
    }

    private static TreeMap<String, Integer> parse(String s) {
        TreeMap<String, Integer> out = new TreeMap<>();
        String body = s.substring(1, s.length() - 1);
        if (body.isEmpty()) return out;
        for (String part : body.split(", ")) {
            int colon = part.indexOf(": ");
            out.put(part.substring(1, colon - 1), Integer.parseInt(part.substring(colon + 2)));
        }
        return out;
    }
}
