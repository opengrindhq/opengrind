#include <string>
#include <unordered_map>
using namespace std;

class FileSystem {
    unordered_map<string, int> values;  // full path -> value

public:
    FileSystem() {}

    bool createPath(string path, int value) {
        if (values.count(path)) return false;
        size_t cut = path.rfind('/');
        string parent = cut == 0 ? "/" : path.substr(0, cut);
        if (parent != "/" && !values.count(parent)) return false;
        values[path] = value;
        return true;
    }

    int get(string path) {
        auto found = values.find(path);
        return found == values.end() ? -1 : found->second;
    }
};
