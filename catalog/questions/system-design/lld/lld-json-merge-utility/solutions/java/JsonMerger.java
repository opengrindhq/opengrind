/** The class the tests call. It only passes calls along. */
class JsonMerger {
    private final Workspace workspace = new Workspace();
    private final Rules rules = new Rules();
    private final Merger merger = new Merger(rules);

    public JsonMerger() {
    }

    public boolean newDoc(String doc) {
        return workspace.create(doc);
    }

    public boolean put(String doc, String path, String value) {
        return workspace.put(doc, path, value);
    }

    public boolean push(String doc, String path, String value) {
        return workspace.push(doc, path, value);
    }

    public String show(String doc) {
        return workspace.show(doc);
    }

    public boolean merge(String base, String update, String target) {
        return workspace.merge(base, update, target, merger);
    }

    public boolean setRule(String path, String mode) {
        return rules.set(path, mode);
    }
}
