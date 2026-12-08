A web address has the form protocol://domain.ru, or protocol://domain.ru/context when there is a context. The protocol is either http or ftp. The domain is a non-empty string of lowercase English letters. The context, if present, is a non-empty string of lowercase English letters, and the top-level part ru always sits between the domain and the context.

You are given a string s that holds the same letters with the punctuation removed: no colons, slashes or dots. The input is always a valid address with its punctuation removed. Rebuild the address and return it in full, with the punctuation put back.

If the string could be split into an address in more than one way, use the split that makes the domain as short as possible.

## Constraints

- `6 <= s.length <= 50`
- `s` contains only lowercase English letters.
