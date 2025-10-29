class Solution:
    def makeEqual(self, words: List[str]) -> bool:
        c = Counter("".join(words))
        for x in c:
            if c[x] % len(words) != 0:
                return False
        
        return(True)
