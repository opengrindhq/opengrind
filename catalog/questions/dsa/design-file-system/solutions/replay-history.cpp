#include <string>
#include <unordered_map>
#include <utility>
#include <vector>
using namespace std;

class FileSystem {
    vector<pair<string, int>> history;  // (path, value) of every create that worked, in order

    static string parentOf(const string& path) {
        size_t cut = path.rfind('/');
        return cut == 0 ? "/" : path.substr(0, cut);
    }

    unordered_map<string, int> replay() const {
        unordered_map<string, int> table;
        for (const auto& [path, value] : history) {
            string parent = parentOf(path);
            if (parent == "/" || table.count(parent)) table[path] = value;
        }
        return table;
    }

public:
    FileSystem() {}

    bool createPath(string path, int value) {
        unordered_map<string, int> table = replay();
        if (table.count(path)) return false;
        string parent = parentOf(path);
        if (parent != "/" && !table.count(parent)) return false;
        history.push_back({path, value});
        return true;
    }

    int get(string path) {
        unordered_map<string, int> table = replay();
        auto found = table.find(path);
        return found == table.end() ? -1 : found->second;
    }
};
