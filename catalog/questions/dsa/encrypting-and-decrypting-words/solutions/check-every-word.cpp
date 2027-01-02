#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Encrypter {
    unordered_map<char, string> codeOf;
    vector<string> dictionary;

public:
    Encrypter(vector<char>& keys, vector<string>& values, vector<string>& dictionary) : dictionary(dictionary) {
        for (size_t i = 0; i < keys.size(); i++) codeOf[keys[i]] = values[i];
    }

    string encrypt(string word1) {
        string out;
        for (char ch : word1) {
            auto it = codeOf.find(ch);
            if (it == codeOf.end()) return "";
            out += it->second;
        }
        return out;
    }

    int decrypt(string word2) {
        int count = 0;
        for (const string& word : dictionary) {
            // The code is empty when a letter of the word is not a key, so it never equals word2.
            string code = encrypt(word);
            if (code == word2) count++;
        }
        return count;
    }
};
