#include <algorithm>
#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class FileSystem {
    struct Folder {
        unordered_map<string, Folder*> folders;
        unordered_map<string, string> files;
    };
    Folder* root;

    vector<string> split(const string& path) {
        vector<string> names;
        string part;
        for (char c : path) {
            if (c == '/') {
                if (!part.empty()) names.push_back(part);
                part.clear();
            } else {
                part += c;
            }
        }
        if (!part.empty()) names.push_back(part);
        return names;
    }

    Folder* folderAt(const vector<string>& names, size_t count) {
        Folder* node = root;
        for (size_t i = 0; i < count; i++) node = node->folders[names[i]];
        return node;
    }

    Folder* child(Folder* parent, const string& name) {
        bool missing = !parent->folders.count(name);
        if (missing) parent->folders[name] = new Folder();
        Folder* below = parent->folders[name];
        return below;
    }

public:
    FileSystem() { root = new Folder(); }

    vector<string> ls(string path) {
        vector<string> names = split(path);
        if (!names.empty()) {
            Folder* above = folderAt(names, names.size() - 1);
            string last = names.back();
            if (above->files.count(last)) return vector<string>{last};
        }
        Folder* folder = folderAt(names, names.size());
        vector<string> listing;
        for (auto& entry : folder->folders) listing.push_back(entry.first);
        for (auto& entry : folder->files) listing.push_back(entry.first);
        sort(listing.begin(), listing.end());
        return listing;
    }

    void mkdir(string path) {
        vector<string> names = split(path);
        Folder* here = root;
        for (const string& name : names) here = child(here, name);
    }

    void addContentToFile(string filePath, string content) {
        vector<string> names = split(filePath);
        Folder* holder = folderAt(names, names.size() - 1);
        string file = names.back();
        string old = holder->files[file];
        holder->files[file] = old + content;
    }

    string readContentFromFile(string filePath) {
        vector<string> names = split(filePath);
        Folder* holder = folderAt(names, names.size() - 1);
        string file = names.back();
        return holder->files[file];
    }
};
