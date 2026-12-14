(function(){
  var EYE='<svg viewBox="0 0 24 22" fill="none" stroke="currentColor" stroke-width="1.6" stroke-linecap="round" stroke-linejoin="round"><path d="M1.500 12C4 7.500 7.700 5.500 12 5.500S20 7.500 22.500 12C20 16.500 16.300 18.500 12 18.500S4 16.500 1.500 12z"/><circle cx="12" cy="12" r="3.500"/><path d="M8 3.500L7 1.500M12 2.500V0.500M16 3.500L17 1.500"/><path class="slash" d="M3 21L21 3"/></svg>';
  document.querySelectorAll('.eye').forEach(function(b){
    b.innerHTML=EYE;
    b.addEventListener('click',function(){
      var i=document.getElementById(b.dataset.for), show=i.type==='password';
      i.type=show?'text':'password';
      b.setAttribute('aria-pressed',show);
      b.setAttribute('aria-label',show?'Ocultar senha':'Mostrar senha');
    });
  });

  var nova=document.getElementById('nova'), conf=document.getElementById('conf'), atual=document.getElementById('atual');
  var bars=document.querySelectorAll('.meter i'), colors=['#ff6b6b','#ffb347','#5e92db','#4cd98a'];
  var fNova=document.getElementById('f-nova'), fConf=document.getElementById('f-conf');
  var hNova=document.getElementById('h-nova'), hConf=document.getElementById('h-conf');

  function score(v){
    var s=0;
    if(v.length>=8)s++;
    if(/[a-z]/.test(v)&&/[A-Z]/.test(v))s++;
    if(/\d/.test(v))s++;
    if(/[^A-Za-z0-9]/.test(v))s++;
    return s;
  }
  function paint(){
    var s=score(nova.value);
    bars.forEach(function(b,i){b.style.background=(nova.value&&i<s)?colors[s-1]:'#262626'});
  }
  function match(){
    var bad=conf.value&&conf.value!==nova.value;
    fConf.classList.toggle('bad',!!bad);
    hConf.textContent=bad?'As senhas não coincidem.':'';
  }
  nova.addEventListener('input',function(){paint();match();fNova.classList.remove('bad');hNova.textContent='Use 8+ caracteres, com letras, números e símbolo.'});
  conf.addEventListener('input',match);

  var toast=document.getElementById('toast');
  document.getElementById('forgot').addEventListener('click',function(){
    toast.style.color='var(--blue-soft)';
    toast.textContent='Enviamos um e-mail de confirmação para você.';
  });
  document.getElementById('form').addEventListener('submit',function(e){
    var ok=true;
    if(!atual.value){atual.focus();ok=false}
    if(score(nova.value)<3){
      fNova.classList.add('bad');hNova.textContent='Senha fraca: use 8+ caracteres, números e símbolo.';
      if(ok)nova.focus();ok=false;
    }
    if(conf.value!==nova.value||!conf.value){fConf.classList.add('bad');hConf.textContent='As senhas não coincidem.';ok=false}
    if(!ok){e.preventDefault();toast.style.color='var(--err)';toast.textContent='Confira os campos acima.';}
  });

  var eq=document.getElementById('eq');
  for(var k=0;k<44;k++){
    var b=document.createElement('b');
    b.style.setProperty('--h',(30+Math.round(Math.abs(Math.sin(k*1.7))*70))+'%');
    b.style.animationDelay=(-k*0.11)+'s';
    eq.appendChild(b);
  }
})();