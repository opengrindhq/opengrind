#include <map>
#include <string>
#include <vector>
using namespace std;

namespace {

// Node 0 is the top level. kids maps a folder name to the node index of that folder.
struct FolderTree {
    vector<map<string, int>> kids;
    vector<int> label;
    vector<int> counts;
    map<string, int> labelIds;

    FolderTree() : kids(1), label(1, 0) {}

    void add(const vector<string>& path) {
        int node = 0;
        for (const string& name : path) {
            auto it = kids[node].find(name);
            if (it == kids[node].end()) {
                kids.push_back(map<string, int>());
                label.push_back(0);
                int child = (int)kids.size() - 1;
                kids[node][name] = child;
                node = child;
            } else {
                node = it->second;
            }
        }
    }

    int labelOf(int node) {
        if (kids[node].empty()) return 0;
        string key;
        for (const auto& kv : kids[node]) {
            int childLabel = labelOf(kv.second);
            key += kv.first + "#" + to_string(childLabel) + ",";
        }
        int id;
        auto it = labelIds.find(key);
        if (it == labelIds.end()) {
            id = (int)labelIds.size() + 1;
            labelIds[key] = id;
        } else {
            id = it->second;
        }
        label[node] = id;
        if ((int)counts.size() <= id) counts.resize(id + 1, 0);
        counts[id]++;
        return id;
    }

    void collect(int node, vector<string>& prefix, vector<vector<string>>& out) {
        for (const auto& kv : kids[node]) {
            int child = kv.second;
            if (!kids[child].empty() && counts[label[child]] > 1) continue;
            prefix.push_back(kv.first);
            out.push_back(prefix);
            collect(child, prefix, out);
            prefix.pop_back();
        }
    }
};

}  // namespace

class Solution {
public:
    vector<vector<string>> deleteDuplicateFolder(vector<vector<string>>& paths) {
        FolderTree tree;
        for (const auto& path : paths) tree.add(path);
        for (const auto& kv : tree.kids[0]) tree.labelOf(kv.second);
        vector<vector<string>> out;
        vector<string> prefix;
        tree.collect(0, prefix, out);
        return out;
    }
};
