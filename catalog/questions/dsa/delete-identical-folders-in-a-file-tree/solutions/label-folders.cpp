#include <map>
#include <memory>
#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
    struct Folder {
        string name;
        map<string, unique_ptr<Folder>> kids;  // sorted by subfolder name
        int label = 0;

        explicit Folder(const string& name) : name(name) {}
    };

    unordered_map<string, int> labels;  // what a folder holds, as text -> its label
    unordered_map<int, int> counts;     // label -> how many folders have it; empty folders are not counted
    vector<vector<string>> kept;

    int labelOf(Folder& folder) {
        if (folder.kids.empty()) {
            folder.label = 0;
            return 0;
        }
        string key;
        for (auto& [name, child] : folder.kids) {
            if (!key.empty()) key += " ";
            key += name + ":" + to_string(labelOf(*child));
        }
        if (!labels.count(key)) {
            int next = (int)labels.size() + 1;
            labels[key] = next;
        }
        folder.label = labels[key];
        counts[folder.label]++;
        return folder.label;
    }

    void collect(Folder& folder, const vector<string>& prefix) {
        for (auto& [name, child] : folder.kids) {
            auto found = counts.find(child->label);
            int copies = found == counts.end() ? 0 : found->second;
            if (copies > 1) continue;
            vector<string> path = prefix;
            path.push_back(name);
            kept.push_back(path);
            collect(*child, path);
        }
    }

public:
    vector<vector<string>> deleteDuplicateFolder(vector<vector<string>>& paths) {
        labels.clear();
        counts.clear();
        kept.clear();
        Folder top("/");
        for (const auto& path : paths) {
            Folder* folder = &top;
            for (const string& name : path) {
                auto& child = folder->kids[name];
                if (!child) child = make_unique<Folder>(name);
                folder = child.get();
            }
        }
        for (auto& [name, child] : top.kids) labelOf(*child);
        collect(top, {});
        return kept;
    }
};
