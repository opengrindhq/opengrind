#include <algorithm>
#include <string>
#include <unordered_map>
#include <unordered_set>
#include <vector>
using namespace std;

class FileSystem {
    unordered_set<string> folders{"/"};
    unordered_map<string, string> contents;

public:
    FileSystem() {}

    vector<string> ls(string path) {
        if (contents.count(path)) return vector<string>{path.substr(path.rfind('/') + 1)};
        string prefix = path == "/" ? "/" : path + "/";
        vector<string> paths(folders.begin(), folders.end());
        for (auto& entry : contents) paths.push_back(entry.first);
        vector<string> names;
        for (const string& stored : paths) {
            bool below = stored != path && stored.compare(0, prefix.size(), prefix) == 0;
            string rest = below ? stored.substr(prefix.size()) : "";
            bool direct = below && rest.find('/') == string::npos;  // a slash means it sits deeper
            if (direct) names.push_back(rest);
        }
        sort(names.begin(), names.end());
        return names;
    }

    void mkdir(string path) {
        for (size_t i = 1; i < path.size(); i++) {
            if (path[i] == '/') folders.insert(path.substr(0, i));
        }
        folders.insert(path);
    }

    void addContentToFile(string filePath, string content) { contents[filePath] += content; }

    string readContentFromFile(string filePath) { return contents[filePath]; }
};
