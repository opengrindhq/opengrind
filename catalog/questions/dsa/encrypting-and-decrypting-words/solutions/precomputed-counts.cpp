#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Encrypter {
    // The code for each key, and how many dictionary words encrypt to each code.
    unordered_map<char, string> codeOf;
    unordered_map<string, int> counts;

    string encryptWord(const string& word) const {
        string out;
        for (char ch : word) {
            auto it = codeOf.find(ch);
            if (it == codeOf.end()) return "";
            out += it->second;
        }
        return out;
    }

public:
    Encrypter(vector<char>& keys, vector<string>& values, vector<string>& dictionary) {
        for (size_t i = 0; i < keys.size(); i++) codeOf[keys[i]] = values[i];
        for (const string& word : dictionary) {
            string code = encryptWord(word);
            if (!code.empty()) counts[code]++;
        }
    }

    string encrypt(string word1) {
        return encryptWord(word1);
    }

    int decrypt(string word2) {
        auto it = counts.find(word2);
        return it == counts.end() ? 0 : it->second;
    }
};
