class Solution {
    public List<String> mergeObjectsById(String[] first, String[] second) {
        List<TreeMap<String, Integer>> a = new ArrayList<>();
        for (String s : first) a.add(parse(s));
        List<TreeMap<String, Integer>> b = new ArrayList<>();
        for (String s : second) b.add(parse(s));
        boolean[] used = new boolean[b.size()];
        List<TreeMap<String, Integer>> out = new ArrayList<>();
        for (TreeMap<String, Integer> x : a) {
            TreeMap<String, Integer> obj = new TreeMap<>(x);
            for (int j = 0; j < b.size(); j++) {
                TreeMap<String, Integer> y = b.get(j);
                if (y.get("id").equals(x.get("id"))) {
                    obj.putAll(y);
                    used[j] = true;
                    break;
                }
            }
            out.add(obj);
        }
        for (int j = 0; j < b.size(); j++) {
            if (!used[j]) out.add(b.get(j));
        }
        out.sort((o, p) -> Integer.compare(o.get("id"), p.get("id")));
        List<String> texts = new ArrayList<>();
        for (TreeMap<String, Integer> o : out) texts.add(write(o));
        return texts;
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

    private static String write(TreeMap<String, Integer> obj) {
        StringBuilder text = new StringBuilder("{\"id\": ").append(obj.get("id"));
        for (Map.Entry<String, Integer> e : obj.entrySet()) {
            if (!e.getKey().equals("id")) text.append(", \"").append(e.getKey()).append("\": ").append(e.getValue());
        }
        return text.append("}").toString();
    }
}
